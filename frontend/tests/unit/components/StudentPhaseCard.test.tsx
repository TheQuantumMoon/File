
import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import {
  describe,
  it,
  expect,
  vi,
  beforeEach,
  afterEach,
} from "vitest";

import StudentPhaseCard from "../../../src/components/StudentPhaseCard";
import { useCharacter } from "../../../src/hooks/useCharacter";

// Mock useCharacter
vi.mock("../../../src/hooks/useCharacter", () => ({
  useCharacter: vi.fn(),
}));

// Mock translations
vi.mock("react-i18next", () => ({
  useTranslation: () => ({
    t: (key: string, options?: { count?: number }) =>
      options?.count !== undefined
        ? `${key}: ${options.count}`
        : key,
  }),
}));

// Mock CategoryItem
vi.mock("../../../src/components/CategoryItem", () => ({
  default: ({
    category,
    userSelectionCount,
    onToggle,
    readOnly,
  }: {
    category: {
      id: string;
      preFilledSlots: number;
    };
    userSelectionCount: number;
    onToggle: (
      categoryId: string,
      index: number,
      isPreFilled: boolean,
      preFilledSlots: number
    ) => void;
    readOnly: boolean;
  }) => (
    <div>
      <p data-testid={`${category.id}-count`}>
        {userSelectionCount}
      </p>

      {//we don't just stop at 3 buttons (like it is in the real Catagory item,) but go further
      // that way we're sure that nothing would break in studentPhaseCard in case if the client wanted more buttons for the life
      [0, 1, 2, 3 , 4].map((index) => (
        <button
          key={index}
          disabled={readOnly}
          onClick={() =>
            onToggle(
              category.id,
              index,
              index < category.preFilledSlots,
              category.preFilledSlots
            )
          }
        >
          {category.id}-{index}
        </button>
      ))}
    </div>
  ),
}));

// Test data
const mockCharacter = {
  profile: {
    id: "character-1",
    nameKey: "characters.test",
  },
  allocatablePoints: 3,
  studentPhase: {
    categories: [
      { id: "volunteering", preFilledSlots: 1 },
      { id: "social", preFilledSlots: 0 },
      { id: "family", preFilledSlots: 0 },
      { id: "education", preFilledSlots: 0 },
      { id: "job_spend", preFilledSlots: 0 },
      { id: "job_save", preFilledSlots: 0 },
      { id: "health", preFilledSlots: 1 },
    ],
  },
};

describe("StudentPhaseCard", () => {
  beforeEach(() => {
    vi.clearAllMocks();

    vi.mocked(useCharacter).mockReturnValue({
      character: mockCharacter,
    } as ReturnType<typeof useCharacter>);

    vi.spyOn(window, "alert").mockImplementation(() => {});
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

   it("disables the next button initially", () => {
    render(<StudentPhaseCard />);

    expect(
     screen.getByRole("button", {
         name: "studentPhase.next_button",
      })
     ).toBeDisabled();
  });

  it("displays the initial remaining points", () => {
    render(<StudentPhaseCard />);

    expect(
      screen.getByText("studentPhase.choices_remaining: 3")
    ).toBeInTheDocument();
  });

  it("adds points when selecting a slot", async () => {
    const user = userEvent.setup();

    render(<StudentPhaseCard />);

    await user.click(
      screen.getByRole("button", { name: "social-0" })
    );

    expect(
      screen.getByTestId("social-count")
    ).toHaveTextContent("1");

    expect(
      screen.getByText("studentPhase.choices_remaining: 2")
    ).toBeInTheDocument();
  });

  it("removes points when deselecting a slot", async () => {
    const user = userEvent.setup();

    render(<StudentPhaseCard />);

    const slot = screen.getByRole("button", {
      name: "social-0",
    });

    await user.click(slot);
        expect(
      screen.getByTestId("social-count")
    ).toHaveTextContent("1");

    await user.click(slot);

    expect(
      screen.getByTestId("social-count")
    ).toHaveTextContent("0");

    expect(
      screen.getByText("studentPhase.choices_remaining: 3")
    ).toBeInTheDocument();
  });

  it("allows selecting multiple points at once", async () => {
    const user = userEvent.setup();

    render(<StudentPhaseCard />);

    await user.click(
      screen.getByRole("button", { name: "social-2" })
    );

    expect(
      screen.getByTestId("social-count")
    ).toHaveTextContent("3");
  });

  it("does not change prefilled slots", async () => {
    const user = userEvent.setup();

    render(<StudentPhaseCard />);

    await user.click(
      screen.getByRole("button", {
        name: "volunteering-0",
      })
    );

    expect(
      screen.getByTestId("volunteering-count")
    ).toHaveTextContent("0");

    expect(
      screen.getByText("studentPhase.choices_remaining: 3")
    ).toBeInTheDocument();
  });

  it("accounts for prefilled slots when adding points", async () => {
    const user = userEvent.setup();

    render(<StudentPhaseCard />);

    await user.click(
      screen.getByRole("button", {
        name: "volunteering-1",
      })
    );

    expect(
      screen.getByTestId("volunteering-count")
    ).toHaveTextContent("1");

    expect(
      screen.getByText("studentPhase.choices_remaining: 2")
    ).toBeInTheDocument();
  });

  it("prevents exceeding the maximum allocatable points", async () => {
    const user = userEvent.setup();

    render(<StudentPhaseCard />);

    await user.click(
      screen.getByRole("button", { name: "social-3" })
    );

    expect(window.alert).toHaveBeenCalledWith(
      "studentPhase.alert_max_choices"
    );

    expect(
      screen.getByTestId("social-count")
    ).toHaveTextContent("0");
  });

  it("prevents exceeding the maximum across categories", async () => {
    const user = userEvent.setup();

    render(<StudentPhaseCard />);

    // Allocate two points to social
    await user.click(
      screen.getByRole("button", { name: "social-1" })
    );

    // Attempt to allocate another two points to family
    await user.click(
      screen.getByRole("button", { name: "family-1" })
    );

    expect(window.alert).toHaveBeenCalledTimes(1);

    expect(
      screen.getByTestId("social-count")
    ).toHaveTextContent("2");

    expect(
      screen.getByTestId("family-count")
    ).toHaveTextContent("0");

    expect(
      screen.getByText("studentPhase.choices_remaining: 1")
    ).toBeInTheDocument();
  });

  it("enables the next button when all points are allocated", async () => {
    const user = userEvent.setup();

    render(<StudentPhaseCard />);

    await user.click(
      screen.getByRole("button", { name: "social-2" })
    );

    expect(
      screen.getByRole("button", {
        name: "studentPhase.next_button",
      })
    ).toBeEnabled();
  });

  it("disables the next button again after removing points", async () => {
    const user = userEvent.setup();

    render(<StudentPhaseCard />);

    const slot = screen.getByRole("button", {
      name: "social-2",
    });

    await user.click(slot);

    const nextButton = screen.getByRole("button", {
      name: "studentPhase.next_button",
    });

    expect(nextButton).toBeEnabled();

    await user.click(slot);

    expect(nextButton).toBeDisabled();
  });

  it("calls onNext with the correct payload", async () => {
    const user = userEvent.setup();
    const onNext = vi.fn();

    render(<StudentPhaseCard onNext={onNext} />);

    await user.click(
      screen.getByRole("button", { name: "social-1" })
    );

    await user.click(
      screen.getByRole("button", { name: "family-0" })
    );

    await user.click(
      screen.getByRole("button", {
        name: "studentPhase.next_button",
      })
    );

    expect(onNext).toHaveBeenCalledTimes(1);

    expect(onNext).toHaveBeenCalledWith({
      characterId: "character-1",
      phase: "studentPhase",
      selections: {
        volunteering: 1,
        social: 2,
        family: 1,
        education: 0,
        job_spend: 0,
        job_save: 0,
        health: 1,
      },
    });
  });

});
