using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using System.Collections.Concurrent; // NECESARIO para un acceso seguro desde múltiples hilos

namespace Model
{
    /// <summary>
    /// Clase base para todas las entidades persistentes del sistema, esta
    /// proporciona los metodos comunes a estas.
    /// </summary>
    public abstract class BaseEntity
    {

        // 1. CACHE ESTATICO: Almacena las PropertyInfo de la clave primaria para cada tipo (T).
        // Se usa ConcurrentDictionary para ser thread-safe (seguro para múltiples hilos).
        private static readonly ConcurrentDictionary<Type, PropertyInfo[]> _primaryKeyPropertiesCache =
            new ConcurrentDictionary<Type, PropertyInfo[]>();
        /// <summary>
        /// Obtiene un listado de objetos llave primaria, independientemente
        /// que sean llaves autoincrementales (long id) o llaves compuestas.
        /// Se usa caching para evitar el OutOfMemoryException.
        /// </summary>
        public List<object> PrimaryKey
        {
            get
            {
                Type entityType = this.GetType();

                // 2. INTENTAR OBTENER DE CACHE
                if (!_primaryKeyPropertiesCache.TryGetValue(entityType, out PropertyInfo[] keyProperties))
                {
                    // 3. CALCULAR Y CACHE: Si no está en cache, se calcula el valor (solo una vez por tipo).
                    keyProperties = (from property in entityType.GetProperties()
                                         // Solo atributos [Key]
                                     where Attribute.IsDefined(property, typeof(KeyAttribute))
                                     // Ordenar por el atributo [Column(Order=x)]
                                     orderby ((ColumnAttribute)property.GetCustomAttributes(false)
                                         .SingleOrDefault(attr => attr is ColumnAttribute))?.Order ascending
                                     select property).ToArray();

                    // Guardar el resultado en el cache para futuras llamadas
                    _primaryKeyPropertiesCache.TryAdd(entityType, keyProperties);
                }

                // 4. EXTRAER VALORES: Ahora solo se obtienen los valores de las propiedades ya encontradas
                return keyProperties.Select(property => property.GetValue(this)).ToList();
            }
        }
    }
}
