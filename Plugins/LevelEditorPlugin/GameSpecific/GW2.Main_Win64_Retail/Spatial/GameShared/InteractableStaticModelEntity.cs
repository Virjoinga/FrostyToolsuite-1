using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "InteractableStaticModelEntityData")]
	public class InteractableStaticModelEntity : StaticModelEntity
	{
		public new dynamic Data => data;

		public InteractableStaticModelEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

