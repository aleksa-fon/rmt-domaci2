using Common.Domain;
using Common.Validation;

namespace Server.Rules;

// Startninu plaćaju lica od 18 do 70 godina, a godine se računaju na dan trke
public class PraviloStartninePoStarosti(int minimalnaStarost = 18, int maksimalnaStarost = 70)
    : IPraviloStartnine
{
    public bool PlacaStartninu(Gradjanin gradjanin, Trka trka)
    {
        int starost = JmbgValidator.Starost(gradjanin.JMBG, trka.DatumVremeStarta);
        return starost >= minimalnaStarost && starost <= maksimalnaStarost;
    }
}
