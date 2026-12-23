using System.Collections.Generic;
using System.Linq;

namespace Iterator
{
    public class Goods
    {
        public string Name, Category;
        public int Price, Sales;
        public Goods(string name, string category, int price, int sales)
        {
            Name = name;
            Category = category;
            Price = price;
            Sales = sales;
        }

        public override string ToString()
        {
            return Category + " • " + Name + " • " + Price + " руб. • Продаж — " + Sales;
        }
    }

    public interface CatalogIterator
    {
        bool HasNext();
        Goods Next();
        List<Goods> Next(int count);
        List<Goods> GetNext(int count);
        void Reset();
    }

    public abstract class BaseIterator : CatalogIterator
    {
        protected List<Goods> items;
        private int index;
        public bool HasNext() { return index < items.Count; }
        public void Reset() { index = 0; }

        public Goods Next()
        {
            if (!HasNext()) return null;
            return items[index++];
        }

        public List<Goods> Next(int count)
        {
            List<Goods> result = GetNext(count);
            index += result.Count;
            return result;
        }

        // Просмотр без изменения позиции.
        public List<Goods> GetNext(int count) { return items.Skip(index).Take(count).ToList(); }
    }

    public class PriceIterator : BaseIterator
    {
        public PriceIterator(List<Goods> goods) { items = goods.OrderBy(g => g.Price).ToList(); }
    }

    public class CategoryIterator : BaseIterator
    {
        public CategoryIterator(List<Goods> goods) { items = goods.OrderBy(g => g.Category).ToList(); }
    }

    public class PopularityIterator : BaseIterator
    {
        public PopularityIterator(List<Goods> goods) { items = goods.OrderByDescending(g => g.Sales).ToList(); }
    }

    public class Catalog
    {
        public CatalogIterator Current;
        public string Read(int count)
        {
            if (!Current.HasNext()) return "Больше нет подходящих товаров.";
            return string.Join("\r\n", Current.Next(count));
        }
    }
}
