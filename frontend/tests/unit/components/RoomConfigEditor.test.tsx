import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import RoomConfigEditor from "../../../src/components/supervisor/RoomConfigEditor";
import {
  getRoomConfig,
  resetRoomConfig,
  RoomConfigApiError,
  updateRoomConfig,
} from "../../../src/services/roomConfigApi";
import type { RoomConfigDto } from "../../../src/types/RoomConfigModel";

vi.mock("../../../src/services/roomConfigApi", async (importOriginal) => {
  const actual = await importOriginal<typeof import("../../../src/services/roomConfigApi")>();
  return {
    ...actual,
    getRoomConfig: vi.fn(),
    updateRoomConfig: vi.fn(),
    resetRoomConfig: vi.fn(),
  };
});

const TRANSLATIONS: Record<string, Record<string, string>> = {
  translation: {
    "characters.char1.name": "Nina",
    "characters.char1.education": "Journalistiek",
    "characters.char1.interests": "Lezen",
    "characters.char1.info": "Droomt van het journaal",
    "characters.char1.experience": "7 jaar",
    "characters.char1.perks": "Geen",
    "characters.char1.job1": "Redactiemedewerker",
  },
  eventData: {
    "events.divorce.title": "SCHEIDING",
    "events.divorce.description": "Verlies van het loon van je partner",
    "events.divorce.options.has_partner.label": "Impact scheiding",
    "events.divorce.options.has_partner.value": "Bekijk loon van je partner",
  },
};

vi.mock("react-i18next", () => ({
  useTranslation: () => ({
    t: (key: string, defaultOrOptions?: string | { defaultValue?: string; ns?: string }) => {
      const ns =
        typeof defaultOrOptions === "object" && defaultOrOptions?.ns
          ? defaultOrOptions.ns
          : "translation";
      if (TRANSLATIONS[ns]?.[key] !== undefined) {
        return TRANSLATIONS[ns][key];
      }
      return typeof defaultOrOptions === "string"
        ? defaultOrOptions
        : (defaultOrOptions?.defaultValue ?? key);
    },
    i18n: {
      exists: (key: string, options?: { ns?: string }) => {
        const ns = options?.ns ?? "translation";
        return TRANSLATIONS[ns]?.[key] !== undefined;
      },
    },
  }),
}));

const createSampleConfig = (): RoomConfigDto => ({
  isLocked: false,
  currency: { code: "EUR", symbol: "€", exchangeRate: 1.0 },
  characters: [
    {
      characterId: "char1",
      name: "characters.char1.name",
      age: 20,
      education: "characters.char1.education",
      interests: "characters.char1.interests",
      description: "characters.char1.info",
      experience: "characters.char1.experience",
      parentalSupport: "/",
      experienceInMonths: 84,
      perks: "characters.char1.perks",
      jobs: [
        {
          jobId: "job1",
          title: "characters.char1.job1",
          brutStart: 2000,
          netStart: 1500,
          brutGrowth: 3000,
          netGrowth: 2200,
          pension: 1800,
          hasBenefits: false,
        },
      ],
    },
  ],
  investments: {
    config: {
      timeHorizonYears: 20,
      inflationRate: 0.02,
      savingsRate: 0.01,
    },
    profiles: [
      {
        id: "neutral",
        nameKey: "Neutral",
        rate: 0.06,
        bullModifier: 0.2,
        bearModifier: -0.2,
      },
    ],
    principalAmounts: [10000],
  },
  dossierData: {
    housing: {
      rent: {
        options: [
          {
            id: "rent_apt_city",
            nameKey: "Appartement stad",
            spaceKey: "5",
            space: 5,
            mobilityKey: "no_car",
            needsCar: false,
            monthly: 900,
          },
        ],
        social_housing_conditions: {
          childDeduction: 200,
          maxIncome: 1600,
          exampleIncome: 2000,
          exampleChildren: 3,
        },
      },
      buy: { options: [] },
    },
    living_costs: {
      options: [
        {
          id: "stay_home",
          nameKey: "Thuis wonen",
          no_children: 500,
          one_child: null,
          two_children: null,
          three_children: null,
        },
      ],
    },
    mobility: {
      transport: { options: [] },
      auto_insurance: { options: [] },
    },
    general_insurance: { options: [] },
    savings: {
      options: [
        {
          id: "savings",
          nameKey: "Spaarrekening",
          amountKey: "a",
          returnKey: "r",
          infoKey: "i",
        },
      ],
    },
  },
  eventCards: [
    {
      id: "divorce",
      title: "events.divorce.title",
      description: "events.divorce.description",
      type: "Fixed",
      options: [
        {
          conditionId: "has_partner",
          labelKey: "events.divorce.options.has_partner.label",
          valueKey: "events.divorce.options.has_partner.value",
          amount: 0,
        },
      ],
    },
  ],
  partners: [],
});

describe("RoomConfigEditor", () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.mocked(getRoomConfig).mockResolvedValue(createSampleConfig());
    vi.mocked(updateRoomConfig).mockImplementation(async (_code, cfg) => structuredClone(cfg));
    vi.mocked(resetRoomConfig).mockResolvedValue(createSampleConfig());
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it("loads room config, allows inline wage edits, and saves via updateRoomConfig", async () => {
    const user = userEvent.setup();
    render(<RoomConfigEditor roomCode="123456" isLocked={false} onClose={vi.fn()} />);

    const netStartInput = await screen.findByLabelText("char1 job1 netStart");
    expect(netStartInput).toHaveValue(1500);

    await user.clear(netStartInput);
    await user.type(netStartInput, "1850");

    expect(screen.getByText("Onopgeslagen wijzigingen")).toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "Opslaan" }));

    await waitFor(() => {
      expect(updateRoomConfig).toHaveBeenCalledTimes(1);
    });
    const [, sentPayload] = vi.mocked(updateRoomConfig).mock.calls[0];
    expect(sentPayload.characters[0].jobs[0].netStart).toBe(1850);
    expect(await screen.findByText("Wijzigingen succesvol opgeslagen.")).toBeInTheDocument();
  });

  it("scales all job wages using the bulk indexation factor and saves", async () => {
    const user = userEvent.setup();
    render(<RoomConfigEditor roomCode="123456" isLocked={false} onClose={vi.fn()} />);

    await screen.findByLabelText("char1 job1 brutStart");

    const factorInput = screen.getByLabelText("Loonindexatie factor");
    expect(factorInput).toHaveValue(1.1);

    await user.click(screen.getByRole("button", { name: "Alle lonen vermenigvuldigen" }));

    expect(screen.getByLabelText("char1 job1 brutStart")).toHaveValue(2200);
    expect(screen.getByLabelText("char1 job1 netStart")).toHaveValue(1650);
    expect(screen.getByLabelText("char1 job1 brutGrowth")).toHaveValue(3300);
    expect(screen.getByLabelText("char1 job1 netGrowth")).toHaveValue(2420);
    expect(screen.getByLabelText("char1 job1 pension")).toHaveValue(1980);

    await user.click(screen.getByRole("button", { name: "Opslaan" }));

    await waitFor(() => {
      expect(updateRoomConfig).toHaveBeenCalledTimes(1);
    });
    const [, sentPayload] = vi.mocked(updateRoomConfig).mock.calls[0];
    expect(sentPayload.characters[0].jobs[0].brutStart).toBe(2200);
    expect(sentPayload.characters[0].jobs[0].netStart).toBe(1650);
  });

  it("allows editing inflation and savings rates on the investments tab", async () => {
    const user = userEvent.setup();
    render(<RoomConfigEditor roomCode="123456" isLocked={false} onClose={vi.fn()} />);

    await screen.findByLabelText("char1 job1 netStart");
    await user.click(screen.getByRole("button", { name: "Inflatie & Rentes" }));

    const inflationInput = screen.getByLabelText("Inflatiepercentage (jaarlijks)");
    expect(inflationInput).toHaveValue(2);

    await user.clear(inflationInput);
    await user.type(inflationInput, "4.5");

    await user.click(screen.getByRole("button", { name: "Opslaan" }));

    await waitFor(() => {
      expect(updateRoomConfig).toHaveBeenCalledTimes(1);
    });
    const [, sentPayload] = vi.mocked(updateRoomConfig).mock.calls[0];
    expect(sentPayload.investments.config.inflationRate).toBe(0.045);
  });

  it("displays backend validation errors and supports reset to defaults", async () => {
    const user = userEvent.setup();
    vi.mocked(updateRoomConfig).mockRejectedValueOnce(
      new RoomConfigApiError("Ongeldige room-configuratie.", 400, {
        "characters[0].jobs[0].netStart": ["Start-nettoloon mag niet negatief zijn."],
      }),
    );

    render(<RoomConfigEditor roomCode="123456" isLocked={false} onClose={vi.fn()} />);

    const netStartInput = await screen.findByLabelText("char1 job1 netStart");
    await user.clear(netStartInput);
    await user.type(netStartInput, "1900");
    await user.click(screen.getByRole("button", { name: "Opslaan" }));

    expect(await screen.findByRole("alert")).toHaveTextContent(
      "Start-nettoloon mag niet negatief zijn.",
    );

    await user.click(screen.getByRole("button", { name: "Reset naar standaardwaarden" }));
    await user.click(screen.getByRole("button", { name: "Ja, reset" }));

    await waitFor(() => {
      expect(resetRoomConfig).toHaveBeenCalledWith("123456");
    });
    expect(await screen.findByText("Standaardwaarden hersteld.")).toBeInTheDocument();
  });

  it("locks editing controls when the game has already started", async () => {
    render(<RoomConfigEditor roomCode="123456" isLocked={true} onClose={vi.fn()} />);

    const netStartInput = await screen.findByLabelText("char1 job1 netStart");
    expect(netStartInput).toBeDisabled();
    expect(screen.getByText("Vergrendeld (spel gestart)")).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Opslaan" })).toBeDisabled();
    expect(screen.getByRole("button", { name: "Reset naar standaardwaarden" })).toBeDisabled();
  });

  it("displays translated readable texts on the TEXTS tab and filters by translated text", async () => {
    const user = userEvent.setup();
    render(<RoomConfigEditor roomCode="123456" isLocked={false} onClose={vi.fn()} />);

    await screen.findByLabelText("char1 job1 netStart");
    await user.click(screen.getByRole("button", { name: "Teksten" }));

    expect(screen.getByLabelText("character char1 name")).toHaveValue("Nina");
    expect(screen.getByLabelText("character char1 description")).toHaveValue(
      "Droomt van het journaal",
    );
    expect(screen.getByLabelText("character char1 job 1 title")).toHaveValue("Redactiemedewerker");
    expect(screen.getByLabelText("event divorce title")).toHaveValue("SCHEIDING");
    expect(screen.getByLabelText("event divorce option 1 label")).toHaveValue("Impact scheiding");
    expect(screen.getByLabelText("event divorce option 1 value")).toHaveValue(
      "Bekijk loon van je partner",
    );

    const searchInput = screen.getByLabelText("Zoek personage of gebeurteniskaart");
    await user.type(searchInput, "scheiding");

    expect(screen.queryByLabelText("character char1 name")).not.toBeInTheDocument();
    expect(screen.getByLabelText("event divorce title")).toBeInTheDocument();
  });

  it("saves edited custom free text without overwriting untouched keys and restores defaults on reset", async () => {
    const user = userEvent.setup();
    render(<RoomConfigEditor roomCode="123456" isLocked={false} onClose={vi.fn()} />);

    await screen.findByLabelText("char1 job1 netStart");
    await user.click(screen.getByRole("button", { name: "Teksten" }));

    const charNameInput = screen.getByLabelText("character char1 name");
    await user.clear(charNameInput);
    await user.type(charNameInput, "Sofie");

    const eventTitleInput = screen.getByLabelText("event divorce title");
    await user.clear(eventTitleInput);
    await user.type(eventTitleInput, "Onverwachte scheiding");

    await user.click(screen.getByRole("button", { name: "Opslaan" }));

    await waitFor(() => {
      expect(updateRoomConfig).toHaveBeenCalledTimes(1);
    });
    const [, sentPayload] = vi.mocked(updateRoomConfig).mock.calls[0];
    expect(sentPayload.characters[0].name).toBe("Sofie");
    expect(sentPayload.characters[0].description).toBe("characters.char1.info");
    expect(sentPayload.eventCards[0].title).toBe("Onverwachte scheiding");
    expect(sentPayload.eventCards[0].description).toBe("events.divorce.description");

    await user.click(screen.getByRole("button", { name: "Reset naar standaardwaarden" }));
    await user.click(screen.getByRole("button", { name: "Ja, reset" }));

    await waitFor(() => {
      expect(resetRoomConfig).toHaveBeenCalledWith("123456");
    });
    expect(screen.getByLabelText("character char1 name")).toHaveValue("Nina");
    expect(screen.getByLabelText("event divorce title")).toHaveValue("SCHEIDING");
  });
});
