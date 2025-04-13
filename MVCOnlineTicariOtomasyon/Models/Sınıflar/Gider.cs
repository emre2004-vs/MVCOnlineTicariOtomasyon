using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCOnlineTicariOtomasyon.Models.Sınıflar
{
	public class Gider
	{
		[Key]
		public int GiderID { get; set; }
        public string Açıklama { get; set; }
		public DateTime Tarih { get; set; }
		public decimal Tutar { get; set; }
    }
}