using System;
using System.Collections.Generic;
using System.Text;

namespace GameDealApp.Features.DB
{
    public interface ICRUD<T> where T : class
    {
        List<T> GetList();
        bool Add(T obj);
        bool Remove(int id);
        bool Update(T obj);
    }
}
