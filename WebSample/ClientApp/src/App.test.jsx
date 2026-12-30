import { afterEach, expect, it, vi } from 'vitest';
import { act } from 'react';
import { createRoot } from 'react-dom/client';
import { MemoryRouter } from 'react-router-dom';
import App from './App';

afterEach(() => vi.unstubAllGlobals());

it.each([
  ['/', 'Cache WebSample'],
  ['/counter', 'Counter'],
  ['/fetch-data', 'Weather forecast with Cache'],
])('renders the %s route', async (path, heading) => {
  vi.stubGlobal('IS_REACT_ACT_ENVIRONMENT', true);
  vi.stubGlobal('fetch', vi.fn(async () => Response.json([{ date: '2026-01-01', summary: 'Sunny' }])));
  const container = document.createElement('div');
  const root = createRoot(container);
  try {
    await act(async () => {
      root.render(<MemoryRouter initialEntries={[path]}><App /></MemoryRouter>);
    });
    expect(container.querySelector('h1').textContent).toBe(heading);
    if (path === '/fetch-data') {
      expect(fetch).toHaveBeenCalledWith('weatherforecast');
      expect(container.querySelector('tbody').textContent).toContain('Sunny');
    }
  } finally {
    await act(async () => root.unmount());
  }
});
