using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WFA_Personel_Kayıt_Uygulamasi
{
    //Kisi ile ilgili işlemleri Db üzerinde gerçekleştiren nesne
    class KisiServices : IRepository
    {
        public void Add(object item)
        {
            if (item is Kisi)
            {
                Kisi eklenecek = item as Kisi;
                LocalDb.Kisiler.Add(eklenecek);
            }
        }

        public void Delete(object id)
        {
           Kisi silinecek= LocalDb.Kisiler.Where(x => x.TcKimlikNo == id.ToString()).FirstOrDefault();
            LocalDb.Kisiler.Remove(silinecek);
        }

        public object Get(object id)
        {
            return LocalDb.Kisiler.Where(x=>x.TcKimlikNo==id.ToString()).FirstOrDefault();
        }

        public object GetAll()
        {
            return LocalDb.Kisiler.ToList();
        }

        public void Update(object item)
        {
            //Yapılacak
        }
    }


}
