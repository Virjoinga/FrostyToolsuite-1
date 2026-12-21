using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "VisualEnvironmentReferenceObjectData")]
	public class VisualEnvironmentReferenceObject : LogicReferenceObject
	{
		public new dynamic Data => data;

		public VisualEnvironmentReferenceObject(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

