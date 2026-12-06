using Entities.Pricing;
using Services.Common;

namespace RTS.Infrastructure;

public static class RtsPricingSeeder
{
    public static void Seed(IDb db)
    {
        if (!db.Set<TircheProduct>().Any())
        {
            db.Set<TircheProduct>().Add(new TircheProduct
            {
                Code = "INDUSTRIAL-TIRCHE",
                Title = "تیرچه صنعتی",
                Description = "محصول پایه برای برآورد قیمت تیرچه صنعتی.",
                SalesUnit = "متر",
                IsEnabled = true
            });
        }

        var zigzagSpecifications = new[]
        {
            new TircheZigzagSpecification
            {
                Code = "ZIGZAG-DOUBLE-5.2",
                Title = "زیگزاگ دوبل ۵٫۲",
                KilogramsPerTirche = 1m,
                IsEnabled = true
            },
            new TircheZigzagSpecification
            {
                Code = "ZIGZAG-CROSS-4.2",
                Title = "زیگزاگ ضربدری ۴٫۲",
                IsEnabled = true
            }
        };

        foreach (var specification in zigzagSpecifications)
        {
            if (!db.Set<TircheZigzagSpecification>().Any(item => item.Code == specification.Code))
                db.Set<TircheZigzagSpecification>().Add(specification);
        }

        db.Save();
    }
}
