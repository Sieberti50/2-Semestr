const axios = require('axios');
const cheerio = require('cheerio');

async function scrapeProducts() {
    try {
        const url = "https://www.lidl.pl/h/elektronarzedzia/h10067532";
        
        const { data } = await axios.get(url, {
            headers: {
                'User-Agent': 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36'
            }
        });

        const $ = cheerio.load(data);
        const products = [];

        $('.cat-prod-row').each((_, el) => {
            const name = $(el).find('.cat-prod-row__name').text().trim();
            const price = $(el).find('.price').text().trim();
            const rating = $(el).find('.review-score').text().trim();

            if (name) {
                products.push({ 
                    name, 
                    price: price || 'Brak ceny', 
                    rating: rating || 'Brak oceny' 
                });
            }
        });

        console.log(products);

    } catch (error) {
        console.error('Błąd:', error.message);
    }
}

scrapeProducts();