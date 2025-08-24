using System;

namespace POO
{
    /// <summary>
    /// Exception personnalisée pour signaler une violation des règles métier
    /// dans le système de location de véhicules.
    /// </summary>
    public class BusinessRuleException : Exception
    {
        /// <summary>
        /// Initialise une nouvelle instance de <see cref="BusinessRuleException"/>.
        /// </summary>
        /// <param name="message">Message décrivant la violation de règle.</param>
        public BusinessRuleException(string message) : base(message) { }
    }
}
