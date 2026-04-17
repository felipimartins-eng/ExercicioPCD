using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarefa6
{
    public abstract class Subject
    {
        protected List<Observer> inscritos = new List<Observer>();
        public abstract void addObserver(Observer newObs);
        public abstract void notifyObservers();
    }
    public abstract class Observer {
        public abstract void update(float newData);
    }

    public class NodoPCD : Subject
    {
        private float absTemp = 0;
        public NodoPCD(float newTemp)
        {
            absTemp = newTemp;
        }
        public override void addObserver(Observer newObs)
        {
            inscritos.Add(newObs);
        }
        public override void notifyObservers()
        {
            foreach(Observer myObs in inscritos)
            {
                myObs.update(absTemp);
            }
        }
        public void SetTemp(float newTemp) => absTemp = newTemp;
        public float GetTemp() => absTemp;
    }

    public class ObserverPCD : Observer
    {
        private string obsName = "Default";
        public ObserverPCD(string name)
        {
            this.obsName = name;
        }
        public override void update(float newData)
        {
            Console.WriteLine($"{obsName} - {newData}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<NodoPCD> nodos = new List<NodoPCD>();
            List<ObserverPCD> leitores = new List<ObserverPCD>();
            var stateList = new List<string> // pedi pra uma IA listar um por um
            {
                "Acre",
                "Alagoas",
                "Amapá",
                "Amazonas",
                "Bahia",
                "Ceará",
                "Distrito Federal",
                "Espírito Santo",
                "Goiás",
                "Maranhão",
                "Mato Grosso",
                "Mato Grosso do Sul",
                "Minas Gerais",
                "Pará",
                "Paraíba",
                "Paraná",
                "Pernambuco",
                "Piauí",
                "Rio de Janeiro",
                "Rio Grande do Norte",
                "Rio Grande do Sul",
                "Rondônia",
                "Roraima",
                "Santa Catarina",
                "São Paulo",
                "Sergipe",
                "Tocantins"
            };
            var temp = 0f;
            foreach (string stateName in stateList) // poderia ser um laco numerico
            {
                var myNode = new NodoPCD(temp);
                nodos.Add(myNode);
                temp += 1;
            }


            foreach (string stateName in stateList)
            {
                var myObs = new ObserverPCD(stateName);
                leitores.Add(myObs);
            }


            foreach (NodoPCD myNode in nodos)
            {
                myNode.SetTemp(myNode.GetTemp() + 1f);
                foreach (ObserverPCD myObs in leitores)
                {
                    myNode.addObserver(myObs);
                }
                myNode.notifyObservers();
            }


        }
    }
}
