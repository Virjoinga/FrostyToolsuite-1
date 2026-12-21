using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LogicVisualEnvironmentReferenceObjectData")]
	public class LogicVisualEnvironmentReferenceObject : VisualEnvironmentReferenceObject
	{
		public new dynamic Data => data;

		public LogicVisualEnvironmentReferenceObject(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

