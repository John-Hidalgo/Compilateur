namespace AnalyseLexicale;
public class Tokenizer
{
    private readonly DFA dfa;
    public Tokenizer(DFA dfa) => this.dfa = dfa;
    public List<(string kind, string value)> Tokenize(string text)
    {
        var tokens = new List<(string, string)>();
        int i = 0;
        int n = text.Length;
        while (i < n)
        {
            if (char.IsWhiteSpace(text[i]))
            {
                i++;
                continue;
            }
            int state = dfa.Start;
            int lastAccept = -1;
            string lastTag = null;
            int j = i;
            while (j < n)
            {
                char sym = text[j];
                var trans = dfa.Transitions.GetValueOrDefault(state);
                if (trans == null)
                {
                    break;
                }
                int next;
                bool found = trans.TryGetValue(sym, out next) || trans.TryGetValue('.', out next);
                if (!found)
                {
                    break;
                }
                state = next;
                j++;
                if (dfa.Accepts.Contains(state))
                {
                    lastAccept = j;
                    lastTag = dfa.AcceptTags[state];
                }
            }
            if (lastAccept < 0)
            {
                tokens.Add(("error", text[i].ToString()));
                i++;
            }
            else
            {
                string lexeme = text[i..lastAccept];
                if (lastTag == "nb" && lastAccept < n)
                {
                    char nextChar = text[lastAccept];
                    if (char.IsLetter(nextChar) || nextChar == '_')
                    {
                        int k = lastAccept;
                        while (k < n && (char.IsLetterOrDigit(text[k]) || text[k] == '_'))
                        {
                            k++;
                        }
                        tokens.Add(("error", text[i..k]));
                        i = k;
                        continue;
                    }
                }
                tokens.Add((lastTag, lexeme));
                i = lastAccept;
            }
        }
        return tokens;
    }
}