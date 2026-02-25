using System;
using System.Collections.Generic;
using System.ServiceModel;

namespace CharacterWcfService
{
    [ServiceContract]
    public interface ICharacterService
    {
        [OperationContract]
        List<string> GetAllNames();

        [OperationContract]
        void AddCharacter(string name);
    }

    public class CharacterService : ICharacterService
    {
        private static List<string> _characters = new List<string>
        {
            "Егор",
            "Леха",
            "Денчик"
        };

        public List<string> GetAllNames()
        {
            return _characters;
        }

        public void AddCharacter(string name)
        {
            _characters.Add(name);
        }
    }
}