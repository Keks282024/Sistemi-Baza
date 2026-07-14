using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class MedjunarodniProjekat
    {
        public virtual int IdProjekta { get; set; }

        public virtual string? Poziv { get; set; }

        public virtual string? GrantAgreementBroj { get; set; }

        public virtual Partner? KoordinatorskaInstitucija { get; set; }
    }
}