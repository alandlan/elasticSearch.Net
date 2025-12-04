using ConsultaProdutos.Model;
using ConsultaProdutos.Repository;

namespace ConsultaProdutos.Helper
{
    public static class SeedProduto
    {
        public static async Task SeedAsync(IProdutoRepository repository)
        {
            var produtos = new List<ProductDocument>
            {
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 1,
                    Name = "Notebook Dell Inspiron 15",
                    Description = "Notebook Dell Inspiron 15, Intel Core i5, 8GB RAM, 256GB SSD.",
                    FullDescription = "Notebook Dell Inspiron 15 3000, com processador Intel Core i5 de 11ª geração, 8GB de memória RAM, SSD de 256GB, tela Full HD de 15,6 polegadas, Windows 11.",
                    ShortDescription = "Notebook Dell i5, 8GB, SSD 256GB.",
                    MainCatalogueName = "Informática",
                    MarketplaceSupplierName = "Dell Brasil",
                    Tags = "notebook,dell,inspiron,informática,ssd",
                    ProductType = "Eletrônico",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 1, Name = "Notebooks", SegmentId = 10, Position = 1, ExternalId = "NBK" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 101, Name = "Computadores", SegmentId = 10, Position = 1, ExternalId = "COMP" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 2,
                    Name = "Smartphone Samsung Galaxy S23",
                    Description = "Smartphone Samsung Galaxy S23, 128GB, 8GB RAM, Tela 6.1\".",
                    FullDescription = "O Samsung Galaxy S23 oferece desempenho avançado com processador Snapdragon, 8GB RAM, 128GB de armazenamento, câmera tripla e bateria de longa duração.",
                    ShortDescription = "Galaxy S23, 128GB, 8GB RAM.",
                    MainCatalogueName = "Telefonia",
                    MarketplaceSupplierName = "Samsung",
                    Tags = "smartphone,samsung,galaxy,s23,telefonia",
                    ProductType = "Eletrônico",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 2, Name = "Smartphones", SegmentId = 20, Position = 1, ExternalId = "SMT" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 102, Name = "Celulares", SegmentId = 20, Position = 1, ExternalId = "CEL" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 3,
                    Name = "Fone de Ouvido JBL Tune 510BT",
                    Description = "Fone de ouvido JBL Tune 510BT, Bluetooth, bateria de 40h.",
                    FullDescription = "O JBL Tune 510BT oferece som puro com tecnologia JBL Pure Bass, conexão Bluetooth 5.0, bateria de até 40 horas e carregamento rápido.",
                    ShortDescription = "Fone JBL Bluetooth, 40h.",
                    MainCatalogueName = "Áudio",
                    MarketplaceSupplierName = "JBL",
                    Tags = "fone,jbl,bluetooth,áudio,headphone",
                    ProductType = "Acessório",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 3, Name = "Fones de Ouvido", SegmentId = 30, Position = 1, ExternalId = "FONE" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 103, Name = "Áudio", SegmentId = 30, Position = 1, ExternalId = "AUDIO" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 4,
                    Name = "Smart TV LG 50'' 4K UHD",
                    Description = "Smart TV LG 50 polegadas, 4K UHD, webOS, HDR.",
                    FullDescription = "A Smart TV LG 50UN7310 oferece resolução 4K UHD, sistema webOS, HDR, inteligência artificial ThinQ AI e conectividade Wi-Fi.",
                    ShortDescription = "Smart TV LG 50'' 4K.",
                    MainCatalogueName = "TV e Vídeo",
                    MarketplaceSupplierName = "LG",
                    Tags = "tv,lg,smart,4k,uhd,video",
                    ProductType = "Eletrônico",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 4, Name = "Televisores", SegmentId = 40, Position = 1, ExternalId = "TV" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 104, Name = "TVs", SegmentId = 40, Position = 1, ExternalId = "TVS" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 5,
                    Name = "Console PlayStation 5",
                    Description = "Console Sony PlayStation 5, SSD 825GB, DualSense.",
                    FullDescription = "O PlayStation 5 traz gráficos de última geração, SSD ultrarrápido de 825GB, controle DualSense com feedback háptico e gatilhos adaptáveis.",
                    ShortDescription = "PS5, SSD 825GB.",
                    MainCatalogueName = "Games",
                    MarketplaceSupplierName = "Sony",
                    Tags = "console,playstation,ps5,sony,games",
                    ProductType = "Eletrônico",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 5, Name = "Consoles", SegmentId = 50, Position = 1, ExternalId = "CONSOLE" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 105, Name = "Videogames", SegmentId = 50, Position = 1, ExternalId = "VIDEOGAME" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 6,
                    Name = "Cadeira Gamer ThunderX3",
                    Description = "Cadeira gamer ThunderX3, ajuste de altura, apoio lombar.",
                    FullDescription = "A cadeira gamer ThunderX3 EC3 oferece conforto ergonômico, ajuste de altura, apoio lombar e design moderno para longas sessões de jogos.",
                    ShortDescription = "Cadeira gamer ThunderX3.",
                    MainCatalogueName = "Móveis",
                    MarketplaceSupplierName = "ThunderX3",
                    Tags = "cadeira,gamer,thunderx3,móveis,escritório",
                    ProductType = "Móvel",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 6, Name = "Cadeiras Gamer", SegmentId = 60, Position = 1, ExternalId = "CADEIRA" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 106, Name = "Cadeiras", SegmentId = 60, Position = 1, ExternalId = "CADEIRAS" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 7,
                    Name = "Impressora HP DeskJet 2774",
                    Description = "Impressora multifuncional HP DeskJet 2774, Wi-Fi.",
                    FullDescription = "A HP DeskJet 2774 é uma impressora multifuncional com conexão Wi-Fi, impressão, digitalização e cópia, ideal para uso doméstico.",
                    ShortDescription = "Impressora HP Wi-Fi.",
                    MainCatalogueName = "Periféricos",
                    MarketplaceSupplierName = "HP",
                    Tags = "impressora,hp,deskjet,periféricos,wi-fi",
                    ProductType = "Periférico",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 7, Name = "Impressoras", SegmentId = 70, Position = 1, ExternalId = "IMP" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 107, Name = "Periféricos", SegmentId = 70, Position = 1, ExternalId = "PERIF" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 8,
                    Name = "Placa de Vídeo NVIDIA RTX 3060",
                    Description = "Placa de vídeo NVIDIA GeForce RTX 3060, 12GB GDDR6.",
                    FullDescription = "A RTX 3060 oferece desempenho avançado para jogos, 12GB de memória GDDR6, Ray Tracing e DLSS para gráficos realistas.",
                    ShortDescription = "RTX 3060, 12GB.",
                    MainCatalogueName = "Informática",
                    MarketplaceSupplierName = "NVIDIA",
                    Tags = "placa,video,rtx3060,nvidia,informática",
                    ProductType = "Componente",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 8, Name = "Placas de Vídeo", SegmentId = 80, Position = 1, ExternalId = "GPU" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 108, Name = "Componentes", SegmentId = 80, Position = 1, ExternalId = "COMP" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 9,
                    Name = "Tablet Apple iPad 9ª Geração",
                    Description = "Tablet Apple iPad 9ª Geração, 64GB, Tela 10.2\".",
                    FullDescription = "O iPad 9ª geração possui tela Retina de 10.2 polegadas, chip A13 Bionic, 64GB de armazenamento e compatibilidade com Apple Pencil.",
                    ShortDescription = "iPad 9ª geração, 64GB.",
                    MainCatalogueName = "Informática",
                    MarketplaceSupplierName = "Apple",
                    Tags = "tablet,apple,ipad,informática,ios",
                    ProductType = "Eletrônico",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 9, Name = "Tablets", SegmentId = 90, Position = 1, ExternalId = "TABLET" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 109, Name = "Tablets", SegmentId = 90, Position = 1, ExternalId = "TABLETS" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 10,
                    Name = "Webcam Logitech C920",
                    Description = "Webcam Logitech C920, Full HD, Microfone embutido.",
                    FullDescription = "A Logitech C920 oferece vídeo Full HD 1080p, microfone estéreo embutido, ideal para videoconferências e streaming.",
                    ShortDescription = "Webcam Logitech Full HD.",
                    MainCatalogueName = "Acessórios",
                    MarketplaceSupplierName = "Logitech",
                    Tags = "webcam,logitech,c920,acessórios,fullhd",
                    ProductType = "Acessório",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 10, Name = "Webcams", SegmentId = 100, Position = 1, ExternalId = "WEBCAM" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 110, Name = "Acessórios", SegmentId = 100, Position = 1, ExternalId = "ACESSORIOS" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 11,
                    Name = "Console Xbox Series X",
                    Description = "Console Microsoft Xbox Series X, SSD 1TB, 4K.",
                    FullDescription = "O Xbox Series X oferece gráficos em 4K, SSD de 1TB, alta performance para jogos, compatibilidade com Xbox Game Pass e controle sem fio.",
                    ShortDescription = "Xbox Series X, SSD 1TB.",
                    MainCatalogueName = "Games",
                    MarketplaceSupplierName = "Microsoft",
                    Tags = "console,xbox,seriesx,microsoft,games",
                    ProductType = "Eletrônico",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 5, Name = "Consoles", SegmentId = 50, Position = 2, ExternalId = "CONSOLE" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 105, Name = "Videogames", SegmentId = 50, Position = 2, ExternalId = "VIDEOGAME" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 12,
                    Name = "Controle Xbox Wireless",
                    Description = "Controle sem fio Xbox, compatível com Series X/S e PC.",
                    FullDescription = "Controle Xbox Wireless, ergonomia aprimorada, conexão Bluetooth, compatível com Xbox Series X/S, Xbox One e PC.",
                    ShortDescription = "Controle Xbox Wireless.",
                    MainCatalogueName = "Games",
                    MarketplaceSupplierName = "Microsoft",
                    Tags = "controle,xbox,wireless,console,games",
                    ProductType = "Acessório",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 11, Name = "Controles", SegmentId = 51, Position = 1, ExternalId = "CONTROLE" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 111, Name = "Acessórios para Games", SegmentId = 51, Position = 1, ExternalId = "ACESSORIOSGAMES" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 13,
                    Name = "Calça Jeans Masculina",
                    Description = "Calça jeans masculina, lavagem escura, modelagem reta.",
                    FullDescription = "Calça jeans masculina, confeccionada em algodão, lavagem escura, modelagem reta, confortável para o dia a dia.",
                    ShortDescription = "Calça jeans masculina.",
                    MainCatalogueName = "Moda",
                    MarketplaceSupplierName = "Levi's",
                    Tags = "calça,jeans,masculina,moda,roupa",
                    ProductType = "Vestuário",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 12, Name = "Calças", SegmentId = 60, Position = 1, ExternalId = "CALCA" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 112, Name = "Roupas Masculinas", SegmentId = 60, Position = 1, ExternalId = "ROUPASMASC" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 14,
                    Name = "Calçado Esportivo Nike Revolution",
                    Description = "Tênis esportivo Nike Revolution, leve e confortável.",
                    FullDescription = "Calçado esportivo Nike Revolution, ideal para corrida e caminhadas, solado emborrachado, design moderno.",
                    ShortDescription = "Tênis Nike Revolution.",
                    MainCatalogueName = "Calçados",
                    MarketplaceSupplierName = "Nike",
                    Tags = "calçado,tenis,nike,esportivo,moda",
                    ProductType = "Calçado",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 13, Name = "Tênis", SegmentId = 61, Position = 1, ExternalId = "TENIS" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 113, Name = "Calçados Esportivos", SegmentId = 61, Position = 1, ExternalId = "CALCADOESP" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 15,
                    Name = "Notebook Lenovo Ideapad 3",
                    Description = "Notebook Lenovo Ideapad 3, Intel Core i3, 4GB RAM, 256GB SSD.",
                    FullDescription = "Notebook Lenovo Ideapad 3, tela 15.6'', Intel Core i3, 4GB RAM, SSD 256GB, Windows 11.",
                    ShortDescription = "Notebook Lenovo i3, 4GB, SSD 256GB.",
                    MainCatalogueName = "Informática",
                    MarketplaceSupplierName = "Lenovo",
                    Tags = "notebook,lenovo,ideapad,informática,ssd",
                    ProductType = "Eletrônico",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 1, Name = "Notebooks", SegmentId = 10, Position = 2, ExternalId = "NBK" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 101, Name = "Computadores", SegmentId = 10, Position = 2, ExternalId = "COMP" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 16,
                    Name = "Smartphone Apple iPhone 13",
                    Description = "Smartphone Apple iPhone 13, 128GB, Tela 6.1\".",
                    FullDescription = "iPhone 13, chip A15 Bionic, 128GB, câmera dupla, tela Super Retina XDR de 6.1 polegadas.",
                    ShortDescription = "iPhone 13, 128GB.",
                    MainCatalogueName = "Telefonia",
                    MarketplaceSupplierName = "Apple",
                    Tags = "smartphone,apple,iphone,13,telefonia",
                    ProductType = "Eletrônico",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 2, Name = "Smartphones", SegmentId = 20, Position = 2, ExternalId = "SMT" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 102, Name = "Celulares", SegmentId = 20, Position = 2, ExternalId = "CEL" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 17,
                    Name = "Fone de Ouvido Sony WH-CH510",
                    Description = "Fone de ouvido Sony WH-CH510, Bluetooth, bateria de 35h.",
                    FullDescription = "Fone de ouvido Sony WH-CH510, conexão Bluetooth, bateria de até 35 horas, design leve e confortável.",
                    ShortDescription = "Fone Sony Bluetooth, 35h.",
                    MainCatalogueName = "Áudio",
                    MarketplaceSupplierName = "Sony",
                    Tags = "fone,sony,bluetooth,áudio,headphone",
                    ProductType = "Acessório",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 3, Name = "Fones de Ouvido", SegmentId = 30, Position = 2, ExternalId = "FONE" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 103, Name = "Áudio", SegmentId = 30, Position = 2, ExternalId = "AUDIO" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 18,
                    Name = "Smart TV Samsung 55'' 4K Crystal",
                    Description = "Smart TV Samsung 55 polegadas, 4K Crystal UHD, HDR.",
                    FullDescription = "Smart TV Samsung 55AU7700, resolução 4K Crystal UHD, HDR, sistema Tizen, conectividade Wi-Fi.",
                    ShortDescription = "Smart TV Samsung 55'' 4K.",
                    MainCatalogueName = "TV e Vídeo",
                    MarketplaceSupplierName = "Samsung",
                    Tags = "tv,samsung,smart,4k,uhd,video",
                    ProductType = "Eletrônico",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 4, Name = "Televisores", SegmentId = 40, Position = 2, ExternalId = "TV" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 104, Name = "TVs", SegmentId = 40, Position = 2, ExternalId = "TVS" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 19,
                    Name = "Placa de Vídeo AMD Radeon RX 6600",
                    Description = "Placa de vídeo AMD Radeon RX 6600, 8GB GDDR6.",
                    FullDescription = "Placa de vídeo AMD Radeon RX 6600, 8GB GDDR6, arquitetura RDNA 2, ideal para jogos em Full HD.",
                    ShortDescription = "Radeon RX 6600, 8GB.",
                    MainCatalogueName = "Informática",
                    MarketplaceSupplierName = "AMD",
                    Tags = "placa,video,rx6600,amd,informática",
                    ProductType = "Componente",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 8, Name = "Placas de Vídeo", SegmentId = 80, Position = 2, ExternalId = "GPU" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 108, Name = "Componentes", SegmentId = 80, Position = 2, ExternalId = "COMP" } }
                },
                new ProductDocument
                {
                    CampaignId = "CAMP2024",
                    ProductId = 20,
                    Name = "Calça Legging Feminina",
                    Description = "Calça legging feminina, preta, tecido elástico.",
                    FullDescription = "Calça legging feminina, ideal para atividades físicas, tecido elástico, ajuste perfeito ao corpo.",
                    ShortDescription = "Calça legging feminina preta.",
                    MainCatalogueName = "Moda",
                    MarketplaceSupplierName = "Adidas",
                    Tags = "calça,legging,feminina,moda,roupa",
                    ProductType = "Vestuário",
                    Categories = new List<ProductCategory> { new ProductCategory { Id = 12, Name = "Calças", SegmentId = 60, Position = 2, ExternalId = "CALCA" } },
                    MarketplaceCategories = new List<ProductCategory> { new ProductCategory { Id = 112, Name = "Roupas Femininas", SegmentId = 60, Position = 2, ExternalId = "ROUPASFEM" } }
                }
            };

            foreach (var produto in produtos)
            {
                await repository.CreateAsync(produto);
            }
        }
    }
}
