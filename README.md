# EmagApp – ScraperFinal

Componenta **ScraperFinal** reprezintă versiunea finală (sau într-o fază avansată) a modulului de scraping din cadrul aplicației **EmagApp**: o aplicație desktop C# WinForms destinată extragerii și interacțiunii automate cu platforma eMag.

##  Caracteristici
- Scraping eficient pentru extragerea informațiilor despre produse (titlu, preț, detalii), cu accent pe rezultate fiabile.
- Logica centrală organizată în clase dedicate (ex. `Site.cs`, eventual `Scraper.cs`).
- Interfață grafică prietenoasă (WinForms) pentru pornirea și afișarea operațiunilor de scraping.
- Structură clară, pregătită pentru extindere: integrare API, export CSV/JSON etc.

##  Tehnologii & Cerințe
- **Limbaj:** C#, .NET Framework (WinForms)  
- **IDE recomandat:** Visual Studio 2017/2019/2022  
- **Dependințe posibile:** biblioteci de HTTP (HttpClient, HtmlAgilityPack etc.), setate în proiect  
- Conexiune la internet (dacă scraping-ul accesează site-ul eMag în timp real)

##  Instalare & utilizare
1. Clonează repository-ul:
   ```bash
   git clone https://github.com/razviman/EmagApp.git
