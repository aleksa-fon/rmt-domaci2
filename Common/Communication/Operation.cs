namespace Common.Communication;

public enum Operation
{
    VratiTrke,               // SK2 - slobodna mesta
    KreirajPrijavu,          // SK3, SK7
    VratiPrijave,            // SK4 - po JMBG + e-mail
    Registracija,            // SK5
    Login,                   // SK6
    Logout,
    VratiMojePrijave,        // SK8
    IzmeniPrijavu,           // SK9
    OtkaziPrijavu,           // SK10
    Kraj                     // klijent se odjavljuje sa servera
}
