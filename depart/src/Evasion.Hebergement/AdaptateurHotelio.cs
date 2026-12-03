namespace Evasion.Hebergement;
using Evasion.Hebergement.Externe;

public class AdaptateurHotelio : IFournisseurHebergement
{
    private readonly HotelioClient _client;

    public AdaptateurHotelio(HotelioClient client) => _client = client;

    public IReadOnlyList<Offre> Rechercher(string ville, DateOnly arrivee, int nuits)
    {
        try
        {
            string checkIn = arrivee.ToString("yyyy-MM-dd");
            
            HotelioHotel[] hotels = _client.Search(ville, checkIn, nuits);
            return hotels.Select(h => new Offre(h.Name, h.NightlyRateCents * nuits / 100m))
                .ToList();    
        }
        catch (HotelioUnavailableException)
        {
            return [];
        }
    }
}