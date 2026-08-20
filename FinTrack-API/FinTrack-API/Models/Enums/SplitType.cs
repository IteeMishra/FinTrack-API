namespace FinTrack_API.Models.Enums
{
      /// <summary>
     /// Defines how an expense should be split among participants.
     /// </summary>

    public enum SplitType
    {
          /// <summary>
         /// Split equally among all participants.
        /// </summary>

        Equal = 0,

        /// <summary>
        /// Custom amounts specified for each participant.
        /// </summary>

        Custom = 1
    }
}