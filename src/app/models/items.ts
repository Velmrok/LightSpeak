export interface Item {
  id: number;
  name: string;
  description: string;
}

export const ITEMS: Item[] = [
  { id: 1, name: 'Element A', description: 'Opis elementu A' },
  { id: 2, name: 'Element B', description: 'Opis elementu B' },
  { id: 3, name: 'Element C', description: 'Opis elementu C' },
];