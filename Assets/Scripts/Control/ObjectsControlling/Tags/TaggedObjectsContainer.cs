using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class TaggedObjectsContainer
{
    private HashSet<TaggedObject> _taggedObjects;

    [Inject]
    public TaggedObjectsContainer(ObjectRegistrator registrator)
    {
        _taggedObjects = registrator.Enumerate().Select(x => x.GetComponent<TaggedObject>()).Where(x => x != null).ToHashSet();
    }

    public T Get<T>(string tag) where T : Component
    {
        TaggedObject taggedObject = _taggedObjects.FirstOrDefault(x => x.Tag == tag);

        if (taggedObject == null)
        {
            Debug.LogError($"Объект с тегом {tag} не зарегистрирован.");
            return null;
        }

        if (!taggedObject.TryGetComponent(out T t))
        {
            Debug.LogError($"На объекте {taggedObject} с тегом {tag} отсутствует компонент типа {typeof(T)}.");
            return null;
        }

        return t;
    }
}
