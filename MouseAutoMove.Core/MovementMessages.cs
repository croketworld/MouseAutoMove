namespace MouseAutoMove.Core;

/// <summary>Explains to people what happened.</summary>
public static class MovementMessages
{
    /// <summary>Gets the text for the start of the movement.</summary>
    /// <param name="time">When it started.</param>
    /// <returns>The text in the current language.</returns>
    public static string Started(TimeOnly time) => Local.T($"Moviendo el ratón desde las {time:HH:mm:ss}.", $"Moving the mouse since {time:HH:mm:ss}.");

    /// <summary>Gets the text for the end of the movement.</summary>
    /// <param name="end">Why it stopped.</param>
    /// <returns>The text in the current language.</returns>
    public static string Ended(MovementEnd end) => end switch
    {
        MovementEnd.MouseInUse => Local.T("Parado: estás usando el ratón.", "Stopped: you are using the mouse."),
        MovementEnd.OverWindow => Local.T("Parado: el ratón ha vuelto a esta ventana.", "Stopped: the mouse is back over this window."),
        MovementEnd.NoScreen => Local.T("No hay ninguna pantalla conectada.", "There is no screen connected."),
        _ => Local.T("Parado.", "Stopped.")
    };
}
