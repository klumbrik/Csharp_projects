namespace JimmyLinq;

public static class ComicAnalyzer
{
    private static PriceRange CalculatePriceRange(Comic comic, IReadOnlyDictionary<int, decimal> prices)
    {
        if (prices[comic.Issue] < 100)
        {
            return PriceRange.Cheap;
        }
        else
        {
            return PriceRange.Expensive;
        }
    }

    public static IEnumerable<IGrouping<PriceRange, Comic>> GroupComicsByPrice(IEnumerable<Comic> comics, IReadOnlyDictionary<int, decimal> prices)
    {
        var groupsOfComics = comics.OrderBy(comic => prices[comic.Issue])
                                    .GroupBy(comic => CalculatePriceRange(comic, prices));
                                    
            /*from comic in comics
                             orderby prices[comic.Issue]
                             group comic by CalculatePriceRange(comic, prices) into priceRangeGroup
                             select priceRangeGroup;*/

        return groupsOfComics;                 
    }


    public static IEnumerable<object> GetReviews(IEnumerable<Comic> comics, IEnumerable<Review> reviews)
    {
        var results = comics.OrderBy(comic => comic.Issue)
            .Join(reviews,
            comic => comic.Issue,
            review => review.Issue,
            (comic, review) => $"{review.Critic} rated #{comic.Issue} '{comic.Name}' {review.Score:0.00}");
            /*
            from comic in comics
                orderby comic.Issue
                join review in reviews on comic.Issue equals review.Issue
                select $"{review.Critic} rated #{comic.Issue} '{comic.Name}' {review.Score:0.00}";*/

        return results;
    }

}