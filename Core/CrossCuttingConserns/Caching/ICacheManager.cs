using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.CrossCuttingConserns.Caching
{
    public interface ICacheManager
    {
        // Liste yada tek bir objede dönebilir
        T Get<T>(string key);
        // daha önce cache de varmı 
        bool IsAdd(string key);

        void Add(string key, object value, int duration);
        object Get(string key);
        void Remove(string key);
        void RemoveByPattern(string pattern);

    }
}
