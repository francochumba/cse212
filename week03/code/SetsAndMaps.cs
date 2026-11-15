using System.Text.Json;

public static class SetsAndMaps
{
    /// <summary>
    /// The words parameter contains a list of two character 
    /// words (lower case, no duplicates). Using sets, find an O(n) 
    /// solution for returning all symmetric pairs of words.  
    ///
    /// For example, if words was: [am, at, ma, if, fi], we would return :
    ///
    /// ["am & ma", "if & fi"]
    ///
    /// The order of the array does not matter, nor does the order of the specific words in each string in the array.
    /// at would not be returned because ta is not in the list of words.
    ///
    /// As a special case, if the letters are the same (example: 'aa') then
    /// it would not match anything else (remember the assumption above
    /// that there were no duplicates) and therefore should not be returned.
    /// </summary>
    /// <param name="words">An array of 2-character words (lowercase, no duplicates)</param>
    public static string[] FindPairs(string[] words)
    {
        // TODO Problem 1 - ADD YOUR CODE HERE
        // 1st Attempt of Solution (without Set) - unfinished

        // Dictionary<string, List<string>> groups = new();
        // Dictionary<string, List<string>> pairs = new();

        // foreach (string word in words)
        // {
        //     List<string> listedWord = new List<string>() {word};
        //     char[] letters = word.ToCharArray();
        //     Array.Sort(letters);
        //     string sortedWord = new string(letters); 
            
        //     if (sortedWord[0] == sortedWord[1])
        //     {
        //         continue;
        //     }

        //     else if (groups.ContainsKey(sortedWord))
        //     {
        //         groups[sortedWord].Add(word);
        //     }
        //     else
        //     {
        //         groups.Add(sortedWord, listedWord);
        //     }
        // }

        HashSet<string> set = words.ToHashSet();
        List<string> pairs = new List<string> ();
        foreach (string word in set)
        {    
            if (word[0] >= word[1])
            {
                continue;
            }
            
            string reversedWord = $"{word[1]}{word[0]}";

            if (set.Contains(reversedWord))
            {
                pairs.Add($"{word} & {reversedWord}");
            }

        }

        return pairs.ToArray();;
    }

    /// <summary>
    /// Read a census file and summarize the degrees (education)
    /// earned by those contained in the file.  The summary
    /// should be stored in a dictionary where the key is the
    /// degree earned and the value is the number of people that 
    /// have earned that degree.  The degree information is in
    /// the 4th column of the file.  There is no header row in the
    /// file.
    /// </summary>
    /// <param name="filename">The name of the file to read</param>
    /// <returns>fixed array of divisors</returns>
    public static Dictionary<string, int> SummarizeDegrees(string filename)
    {
        var degrees = new Dictionary<string, int>();
        foreach (var line in File.ReadLines(filename))
        {
            var fields = line.Split(",");
            string degree = fields[3];
            if (!degrees.ContainsKey(degree))
            {
                degrees.Add(degree, 1);
            }
            else
            {
                degrees[degree]++;
            }

            // TODO Problem 2 - ADD YOUR CODE HERE
        }

        return degrees;
    }

    /// <summary>
    /// Determine if 'word1' and 'word2' are anagrams.  An anagram
    /// is when the same letters in a word are re-organized into a 
    /// new word.  A dictionary is used to solve the problem.
    /// 
    /// Examples:
    /// is_anagram("CAT","ACT") would return true
    /// is_anagram("DOG","GOOD") would return false because GOOD has 2 O's
    /// 
    /// Important Note: When determining if two words are anagrams, you
    /// should ignore any spaces.  You should also ignore cases.  For 
    /// example, 'Ab' and 'Ba' should be considered anagrams
    /// 
    /// Reminder: You can access a letter by index in a string by 
    /// using the [] notation.
    /// </summary>
    public static bool IsAnagram(string word1, string word2)
    {
        var letters1 = new Dictionary<char, int>();
        var letters2 = new Dictionary<char, int>();
        string cleanWord1 = word1.ToLower().Replace(" ", "");
        string cleanWord2 = word2.ToLower().Replace(" ", "");

        foreach(char letter in cleanWord1)
        {
            if (!letters1.ContainsKey(letter))
            {
                letters1.Add(letter, 1);
            }
            else
            {
                letters1[letter]++;
            }
        }

        foreach(char letter in cleanWord2)
        {
            if (!letters2.ContainsKey(letter))
            {
                letters2.Add(letter, 1);
            }
            else
            {
                letters2[letter]++;
            }
        }
        
        if (letters1.Count() != letters2.Count())
            {
                return false;
            }

        foreach(char letter in letters1.Keys)
        {
            
            if (!letters2.ContainsKey(letter) || letters1[letter] != letters2[letter])
            {
                return false;
            }
            else
            {
                ;
            }
        }
        return true;
    }

    /// <summary>
    /// This function will read JSON (Javascript Object Notation) data from the 
    /// United States Geological Service (USGS) consisting of earthquake data.
    /// The data will include all earthquakes in the current day.
    /// 
    /// JSON data is organized into a dictionary. After reading the data using
    /// the built-in HTTP client library, this function will return a list of all
    /// earthquake locations ('place' attribute) and magnitudes ('mag' attribute).
    /// Additional information about the format of the JSON data can be found 
    /// at this website:  
    /// 
    /// https://earthquake.usgs.gov/earthquakes/feed/v1.0/geojson.php
    /// 
    /// </summary>
    public static string[] EarthquakeDailySummary()
    {
        const string uri = "https://earthquake.usgs.gov/earthquakes/feed/v1.0/summary/all_day.geojson";
        using var client = new HttpClient();
        using var getRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);
        using var jsonStream = client.Send(getRequestMessage).Content.ReadAsStream();
        using var reader = new StreamReader(jsonStream);
        var json = reader.ReadToEnd();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        var featureCollection = JsonSerializer.Deserialize<FeatureCollection>(json, options);

        // TODO Problem 5:
        // 1. Add code in FeatureCollection.cs to describe the JSON using classes and properties 
        // on those classes so that the call to Deserialize above works properly.
        // 2. Add code below to create a string out each place a earthquake has happened today and its magitude.
        // 3. Return an array of these string descriptions.

        List<string> results = new List<string> ();
        foreach (var feature in featureCollection.features)
        {
            string result = $"{feature.properties.Place} - Mag {feature.properties.Mag}";
            results.Add(result);
        }

        return results.ToArray();
    }
}