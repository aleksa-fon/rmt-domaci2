using Common.Domain;

namespace Server.Rules;

// Strategy: ko plaća startninu. Ako se pravilo promeni (popust, besplatno za VIP...),
// dodaje se nova implementacija, a sistemske operacije se ne menjaju.
public interface IPraviloStartnine
{
    bool PlacaStartninu(Gradjanin gradjanin, Trka trka);
}
