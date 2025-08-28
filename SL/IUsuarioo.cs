using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace SL
{
    // [ServiceContract]
    // Este atributo marca a la interfaz (IService1) como un contrato de servicio.
    // Esta interfaz define un servicio que puede ser expuesto y consumido por otras aplicaciones.
    // Es el primer paso para crear un servicio web.
    [ServiceContract]

    // public interface IService1
    //Declara una interfaz pública llamada IService1. Una interfaz define un "contrato", es decir, un conjunto de métodos que una clase debe implementar.
    //En este contexto, cualquier clase que implemente IService1 debe proporcionar la lógica para los métodos Add, Update y Delete.
    public interface IUsuarioo
    {
        // [OperationContract]
        // Este atributo se aplica a los métodos dentro de la interfaz y los marca como operaciones de servicio.
        // Indica que estos métodos pueden ser llamados de forma remota por los clientes del servicio.
        // Si un método en la interfaz no tiene este atributo, no será visible para los clientes externos.
        [OperationContract]
        SL.Result Add(ML.MLUsuario usuario); //firma de metodo

        [OperationContract]
        SL.Result Update(ML.MLUsuario usuario); //firma de metodo

        [OperationContract]
        SL.Result Delete(int IdUsuario); //firma de metodo

        [OperationContract]

        // [ServiceKnownType]
        // Es un atributo en .NET que se utiliza para indicar a un servicio web (típicamente en WCF) que debe conocer y poder serializar
        // un tipo de dato específico.
        [ServiceKnownType(typeof(ML.MLUsuario))]
        SL.Result GetAll();

        [OperationContract]
        [ServiceKnownType(typeof(ML.MLUsuario))]
        SL.Result GetById(int IdUsuario);
    }

    // [DataContract]
    // Esto es un atributo que le dice al servicio que esta clase es un "contrato de datos".
    // En otras palabras, le indica que esta clase puede ser convertida a un formato(como XML o JSON) y enviada a través de una red a otra aplicación.
    // Es lo que hace posible la comunicación entre el servicio y sus clientes.

    [DataContract]
    public class Result
    {
        // [DataMember]
        // Este atributo se coloca sobre cada propiedad que quieres que sea parte del "contrato de datos".
        // Le dice al servicio qué propiedades de la clase deben ser incluidas cuando el objeto sea serializado (convertido a un formato para envío).
        [DataMember]
        public bool Correct { get; set; }
        [DataMember]
        public string ErrorMessage { get; set; }
        [DataMember]
        public object Object { get; set; }

        [DataMember]
        public List<object> Objects { get; set; }

        [DataMember]
        public Exception Ex { get; set; }
    }
}
