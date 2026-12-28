import { describe, expect, it } from 'vitest';
import { render, screen } from '@testing-library/react';
import App from './App';

// T01 (Habilitadora): la suite de la web corre y la aplicación vacía se monta.
describe('App', () => {
  it('T01_la_web_vacia_se_monta', () => {
    render(<App />);

    expect(screen.getByRole('heading', { name: 'Agro Culiacán' })).toBeInTheDocument();
  });
});
