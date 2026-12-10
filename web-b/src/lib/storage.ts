// localStorage puede no estar disponible (modo privado, bloqueado): nunca debe romper la página.
export const storage = {
  get(key: string): string | null {
    try { return localStorage.getItem(key); } catch { return null; }
  },
  set(key: string, value: string): void {
    try { localStorage.setItem(key, value); } catch { /* sin persistencia */ }
  },
};
