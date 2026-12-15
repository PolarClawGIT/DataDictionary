using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json.Nodes;

namespace DataDictionary.BusinessLayer.AppScripting
{
    /// <summary>
    /// Extension support for JSon Builders.
    /// </summary>
    public static class JSonBuilderExtension
    {
        /// <summary>
        /// Try to Parse a String into JSon
        /// </summary>
        /// <param name="source"></param>
        /// <param name="document"></param>
        /// <param name="exception"></param>
        /// <returns></returns>
        public static Boolean TryParse(this String source, [NotNullWhen(true)] out JsonNode? document, [NotNullWhen(false)] out Exception? exception)
        {
            document = null;
            exception = null;

            try
            { document = JsonNode.Parse(source); }
            catch (Exception ex)
            { exception = ex; }

            return exception is null;
        }

        /// <summary>
        /// Format JSON into a String that is easy to read.
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static String Format(this JsonNode source)
        { return source.ToJsonString(new System.Text.Json.JsonSerializerOptions() { WriteIndented = true }); }
    }
}
