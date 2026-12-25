using System;

namespace FangsHonor
{
    /// <summary>
    /// A static field that is part of the journey: the save writes it and puts it back (<see cref="StareaJocului"/>, which
    /// also says what kinds of values it knows). The game keeps all its state in statics, so this is all that a new
    /// piece of state has to do to be saved: [Salvat] on the field, [field: Salvat] on a property that holds its own
    /// value. Every other static says with [Uitat] why it is not saved; the check of the saves
    /// (<see cref="StareaJocului.Nemarcate"/>) names those that say neither.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SalvatAttribute : Attribute
    {
        /// <summary>Its name in the file; null = its own ("Grupul.Monede"). For a field moved or renamed since: the old
        /// name, so that the journeys already saved keep it.</summary>
        public readonly string nume;

        public SalvatAttribute(string nume = null) => this.nume = nume;
    }

    /// <summary>A static field left out of the saves on purpose, and why.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class UitatAttribute : Attribute
    {
        public readonly string deCe;

        public UitatAttribute(string deCe) => this.deCe = deCe;
    }

    /// <summary>A static method with no parameters, called once all the fields of a save are back, before any scene opens:
    /// what has to be put right after it.</summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class DupaIncarcareAttribute : Attribute { }

    /// <summary>Told once its fields are read from a save (a piece of gear: its name and its armour may have changed in
    /// the game since).</summary>
    public interface ICitit
    {
        void Citit();
    }
}
