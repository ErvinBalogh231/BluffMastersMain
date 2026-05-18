export class FileReader {
    
    /**
     * Loads pre-flop probability data from CSV file
     * @returns Map with hand strings as keys and hand type probabilities as values
     */
    public static async loadPreFlopData(): Promise<Map<string, Map<string, number>>> {
        const preFlopData = new Map<string, Map<string, number>>();
        
        try {
            const response = await fetch('/starting_hand_probabilities.csv');
            const csvText = await response.text();

            const lines = csvText.trim().split('\n');
            const headers = lines[0].split(',').slice(1); // Első oszlop a kéz string, utána a hand típusok

            // Végigmegyünk a sorokon és betöltjük a Map-be
            for (let i = 1; i < lines.length; i++) {
                const row = lines[i].split(',');
                const handString = row[0];
                const handProbabilities = new Map<string, number>();
                
                // Minden oszlophoz (hand type) hozzáadjuk a valószínűséget
                for (let j = 0; j < headers.length; j++) {
                    const handType = headers[j];
                    const probability = parseFloat(row[j + 1]) * 100; // Százalékra váltás
                    handProbabilities.set(handType, probability);
                }
                
                preFlopData.set(handString, handProbabilities);
            }

            console.log('Pre-flop probabilities loaded:', preFlopData.size, 'hands');
        } catch (error) {
            console.error('Error loading pre-flop CSV:', error);
        }
        
        return preFlopData;
    }

}