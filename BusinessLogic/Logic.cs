using Model;
using DataAccessLayer;

namespace BusinessLogic
{
    public class Logic : ILogic
    {
        private readonly IRepository<Agent> _repository;

        private bool _isEntityFramework = true;

        public Logic()
        {
            if (_isEntityFramework)
                _repository = new EntityRepository<Agent>();
            else
                _repository = new DapperRepository<Agent>();
        }

        public void Add(Agent agent)
        {
            Validate(agent);
            Agent newAgent = Copy(agent);
            newAgent.Id = 0;
            _repository.Add(newAgent);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }

        public List<Agent> ReadAll()
        {
            return _repository.ReadAll();
        }

        public Agent? ReadById(int id)
        {
            return _repository.ReadById(id);
        }

        public void Update(Agent agent)
        {
            Validate(agent);
            if (_repository.ReadById(agent.Id) == null)
                throw new ArgumentException("Агент не найден.");
            _repository.Update(Copy(agent));
        }

        public List<Agent> FilterByFaction(string faction)
        {
            List<Agent> result = new List<Agent>();
            foreach (Agent agent in _repository.ReadAll())
            {
                if (agent.Faction.Contains(faction.Trim(), StringComparison.OrdinalIgnoreCase))
                    result.Add(agent);
            }
            return result;
        }

        public Dictionary<string, int> GroupByAttribute()
        {
            Dictionary<string, int> result = new Dictionary<string, int>();
            foreach (Agent agent in _repository.ReadAll())
            {
                if (result.ContainsKey(agent.Attribute))
                    result[agent.Attribute]++;
                else
                    result.Add(agent.Attribute, 1);
            }
            return result;
        }

        private void Validate(Agent agent)
        {
            if (string.IsNullOrWhiteSpace(agent.Name) || string.IsNullOrWhiteSpace(agent.Faction) ||
                string.IsNullOrWhiteSpace(agent.Attribute) || string.IsNullOrWhiteSpace(agent.Specialty))
                throw new ArgumentException("Заполните имя, фракцию, атрибут и специализацию.");
            if (agent.Rank != "A" && agent.Rank != "S")
                throw new ArgumentException("Ранг должен быть A или S.");
        }

        private Agent Copy(Agent agent)
        {
            return new Agent
            {
                Id = agent.Id,
                Name = agent.Name,
                Faction = agent.Faction,
                Attribute = agent.Attribute,
                Specialty = agent.Specialty,
                Rank = agent.Rank,
                ImageFile = agent.ImageFile
            };
        }
    }
}
