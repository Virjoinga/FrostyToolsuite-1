using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DestructionDebrisReferenceObjectData")]
	public class DestructionDebrisReferenceObject : SpatialReferenceObject
	{
		public new dynamic Data => data;

		public DestructionDebrisReferenceObject(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

