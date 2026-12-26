namespace MouseAutoMove.Core;

/// <summary>Why the mouse is no longer moved.</summary>
public enum MovementEnd
{
    /// <summary>Somebody asked to stop.</summary>
    Stopped,

    /// <summary>Somebody is using the mouse.</summary>
    MouseInUse,

    /// <summary>The pointer came back to the window that asked for it.</summary>
    OverWindow,

    /// <summary>There is no screen.</summary>
    NoScreen
}
