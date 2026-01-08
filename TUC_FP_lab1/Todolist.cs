using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TUC_FP_lab1
{
    public class TodoList
    {
        private readonly List<string> _uppgifter = new();

        public IReadOnlyList<string> Uppgifter => _uppgifter;

        public bool LäggTillUppgift(string? uppgift)
        {
            if (string.IsNullOrWhiteSpace(uppgift))
            
                return false;
     
            _uppgifter.Add(uppgift.Trim());
            return true;
        }

        public void TaBortUppgift(int index)
        {
            if (index < 0 || index >= _uppgifter.Count)
                return;

            _uppgifter.RemoveAt(index);


        }
    }
}
