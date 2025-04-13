using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCOnlineTicariOtomasyon.Models.Sınıflar
{
	public class SatışHareket
	{
		[Key]
		public int SatışID { get; set; }
		public DateTime Tarih { get; set; }
		public int Adet { get; set; }
		public decimal Fiyat { get; set; }
		public decimal ToplamTutar { get; set; }
		public Ürün Ürün { get; set; }
		public Cariler Cariler { get; set; }
		public Personel Personel { get; set; }
	}
}