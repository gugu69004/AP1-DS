using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ex1
{
    internal class carro
    {
        internal class Exercicio1
        {
            internal class Carro
            {

                private string _placa;
                private string _chassi;
                private string _motor;
                private string _farol;


                public Carro()
                {
                    this._placa = null;
                    this._chassi = null;
                    this._motor = null;
                    this._farol = null;
                }


                public Carro(string novaPlaca, string novoChassi, string novoMotor, string novoFarol)
                {
                    this._placa = novaPlaca;
                    this._chassi = novoChassi;
                    this._motor = novoMotor;
                    this._farol = novoFarol;
                }



                public string get_placa() => this._placa;
                public void set_placa(string novaPlaca) => this._placa = novaPlaca;

                public string get_chassi() => this._chassi;
                public void set_chassi(string novoChassi) => this._chassi = novoChassi;

                public string get_motor() => this._motor;
                public void set_motor(string novoMotor) => this._motor = novoMotor;

                public string get_farol() => this._farol;
                public void set_farol(string novoFarol) => this._farol = novoFarol;



                public void Dirigir()
                {

                    Console.WriteLine("O carro está sendo dirigido...");
                }

                public void Frear()
                {

                    Console.WriteLine("O carro está freando...");
                }
            }
        }
    }
}
