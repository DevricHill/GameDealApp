using System;
using System.Collections.Generic;
using System.Text;

namespace GameDealApp.Main_Features.Services
{
    public interface ICRUD<T> where T : class
    {
        List<T> GetList();
        bool Add(T obj);
        bool Remove(int id);
        bool Update(T obj);
    }
}
