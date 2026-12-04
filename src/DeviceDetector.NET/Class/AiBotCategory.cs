using System;

namespace DeviceDetectorNET.Class
{
    /// <summary>
    /// Normalized categories of AI-related bots, derived from the bot category in bots.yml.
    /// </summary>
    public static class AiBotCategory
    {
        /// <summary>Crawlers collecting data for AI model training.</summary>
        public const string Training = "ai_training";

        /// <summary>Crawlers indexing content for AI-powered search.</summary>
        public const string Search = "ai_search";

        /// <summary>Assistants and agents fetching pages on behalf of a user.</summary>
        public const string User = "ai_user";

        /// <summary>Known AI-related bots without a more specific purpose.</summary>
        public const string Other = "ai_other";

        /// <summary>
        /// Maps a bots.yml category to a normalized AI category, or null when the bot is not AI-related.
        /// </summary>
        public static string FromBotCategory(string botCategory)
        {
            if (string.IsNullOrWhiteSpace(botCategory))
                return null;

            var category = botCategory.Trim();

            if (category.Equals("AI Data Scraper", StringComparison.OrdinalIgnoreCase))
                return Training;
            if (category.Equals("AI Search Crawler", StringComparison.OrdinalIgnoreCase))
                return Search;
            if (category.Equals("AI Assistant", StringComparison.OrdinalIgnoreCase) ||
                category.Equals("AI Agent", StringComparison.OrdinalIgnoreCase))
                return User;
            if (category.StartsWith("AI ", StringComparison.OrdinalIgnoreCase))
                return Other;

            return null;
        }
    }
}
