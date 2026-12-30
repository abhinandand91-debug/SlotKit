/** Writes credits the same way everywhere: 12500 becomes "12,500". */
export function formatCredits(credits: number): string
{
    return credits.toString().replace(/\B(?=(\d{3})+$)/g, ',');
}
