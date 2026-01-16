using System.Collections.Generic;
using UnityEngine;

public class DialogueParser : MonoBehaviour
{
    public Dialogue[] Parse(string _CSVFilieName)
    {
        List<Dialogue> dialgoueList = new List<Dialogue>(); 
        TextAsset csvData = Resources.Load<TextAsset>(_CSVFilieName);
        string[] data = csvData.text.Split(new char[] { '\n' });

        for (int i = 1; i < data.Length;)
        {
            string[] row = data[i].Split(new char[] { ',' });
            Dialogue dialgoue = new Dialogue();
            dialgoue.name = row[1];
            List<string> contextList = new List<string>();
            do
            {
                contextList.Add(row[2]);
                if (++i < data.Length)
                    row = data[i].Split(new char[] { ',' });
                else break;
            }
            while (row[0].ToString() == "");
            dialgoue.contexts = contextList.ToArray();
            dialgoueList.Add(dialgoue);
        }
        return dialgoueList.ToArray();
    }
}