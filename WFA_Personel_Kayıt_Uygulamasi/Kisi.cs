using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WFA_Personel_Kayıt_Uygulamasi
{
    class Kisi
    {
        private string _tcKimlikNo;
        public string TcKimlikNo
        {
            get { return _tcKimlikNo; }
            set 
            {
                foreach (var item in value)
                {
                    if (!char.IsDigit(item))
                    {
                        throw new Exception($"Türkiye Cumhuriyeti Vatandaşlık Numarası Sadece Rakam İçermeli => girdiğiniz son değer {item}");
                    }
                }
                if (value.Length>11)
                {
                    throw new Exception("Türkiye Cumhuriyeti Vatandaşlık Numarası 11 Karakterden Fazla Olamaz");
                }    
                _tcKimlikNo = value;
            }
        }
        public string Ad { get; set; }
        public string Soyad { get; set; }

        string _email;
        public string Email
        {
            get => _email;
            set
            {
                if (!value.Contains('@'))
                {
                    throw new Exception("Mail girişi yaparken @ karakteri kullanılmalı...");
                }
                _email = value;
            }
        }
        public string Telefon { get; set; }

    }
}
