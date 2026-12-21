using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "LogicVisualEnvironmentReferenceObjectData")]
	public class LogicVisualEnvironmentReferenceObject : ReferenceObject
	{
		public new dynamic Data => data;

		public LogicVisualEnvironmentReferenceObject(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

