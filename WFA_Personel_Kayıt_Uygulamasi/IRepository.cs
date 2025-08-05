using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WFA_Personel_Kayıt_Uygulamasi
{
    interface IRepository
    {
        void Add(object item);
        void Update(object item);
        void Delete(object id);

        object Get(object id);
        object GetAll();

    }
}
