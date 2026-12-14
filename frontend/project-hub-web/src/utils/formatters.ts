export function formatDate(iso: string | null): string {
  if (!iso) return "Por definir";
  return new Date(iso).toLocaleDateString("es-CO", {
    year: "numeric",
    month: "short",
    day: "numeric",
  });
}