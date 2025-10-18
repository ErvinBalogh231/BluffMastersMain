/**
 * Utility class for styling-related functions
 */
export class StylingUtils {

    // Returns a color based on percentage value (0-100)
    static getPercentageColor(percentage: number): string {
        // 0-30%: Red to Orange
        if (percentage < 30) {
            const ratio = percentage / 30;
            return this.interpolateColor('#db3636ff', '#FF9800', ratio);
        }
        // 30-40%: Orange to Yellow
        else if (percentage < 40) {
            const ratio = (percentage - 30) / 10;
            return this.interpolateColor('#FF9800', '#FFC107', ratio);
        }
        // 40-60%: Yellow to Light Green
        else if (percentage < 60) {
            const ratio = (percentage - 40) / 20;
            return this.interpolateColor('#FFC107', '#8BC34A', ratio);
        }
        // 60-100%: Light Green to Green
        else {
            const ratio = (percentage - 60) / 40;
            return this.interpolateColor('#8BC34A', '#3cb940ff', ratio);
        }
    }

    /**
     * Interpolates between two hex colors based on a ratio (0-1)
     * @param color1 Starting color in hex format (e.g., '#db3636ff')
     * @param color2 Ending color in hex format (e.g., '#00FF00')
     * @param ratio Value between 0 and 1 (0 = color1, 1 = color2)
     * @returns RGB color string (e.g., 'rgb(255, 128, 0)')
     */
    static interpolateColor(color1: string, color2: string, ratio: number): string {
        const hex = (color: string) => {
            const r = parseInt(color.substring(1, 3), 16);
            const g = parseInt(color.substring(3, 5), 16);
            const b = parseInt(color.substring(5, 7), 16);
            return { r, g, b };
        };

        const c1 = hex(color1);
        const c2 = hex(color2);

        const r = Math.round(c1.r + (c2.r - c1.r) * ratio);
        const g = Math.round(c1.g + (c2.g - c1.g) * ratio);
        const b = Math.round(c1.b + (c2.b - c1.b) * ratio);

        return `rgb(${r}, ${g}, ${b})`;
    }

    static getPercentageGradient(percentage: number): string {
        const targetColor = this.getPercentageColor(percentage);
        return `linear-gradient(to right, #db3636ff, ${targetColor})`;
    }
}
