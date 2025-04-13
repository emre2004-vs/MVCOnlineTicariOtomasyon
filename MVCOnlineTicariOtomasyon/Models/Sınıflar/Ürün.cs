using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MVCOnlineTicariOtomasyon.Models.Sınıflar
{
	public class Ürün
	{
		[Key]
		public int ÜrünID { get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(30)]
        public string ÜrünAd { get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(30)]
        public string Marka { get; set; }
        public decimal AlışFiyat { get; set; }
        public decimal SatışFiyat { get; set; }
        public bool Durum { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(250)]
        public string ÜrünGörsel { get; set; }
        public Kategori Kategori { get; set; }
        public ICollection<SatışHareket> SatışHarekets { get; set; }
    }
}