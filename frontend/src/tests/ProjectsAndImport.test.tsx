import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { ImportPage } from '../pages/ImportPage';
import { ProjectsPage } from '../pages/ProjectsPage';

vi.mock('../context/useUserData', () => ({
  default: () => ({ role: 'Admin' }),
}));

describe('ProjectsPage en ImportPage flow', () => {
  beforeEach(() => {
    sessionStorage.clear();
  });

  it('toont projecten en activeert Upload to CKAN na switch naar Finaalfase', async () => {
    render(
      <MemoryRouter>
        <ProjectsPage />
      </MemoryRouter>,
    );

    expect(
      await screen.findByText('Bodemkwaliteit Leievallei Q4'),
    ).toBeTruthy();

    fireEvent.click(screen.getByRole('button', { name: 'Zet op Finaalfase' }));

    await waitFor(() => {
      expect(
        screen.getAllByRole('button', { name: 'Upload to CKAN' }).length,
      ).toBe(2);
    });
  });

  it('toont het gecombineerde download- en uploadformulier op ImportPage', () => {
    render(
      <MemoryRouter>
        <ImportPage />
      </MemoryRouter>,
    );

    expect(
      screen.getByRole('button', { name: /Download HWT Sjabloon/i }),
    ).toBeTruthy();
    expect(
      screen.getByRole('button', { name: /Project uploaden/i }),
    ).toBeTruthy();
  });
});