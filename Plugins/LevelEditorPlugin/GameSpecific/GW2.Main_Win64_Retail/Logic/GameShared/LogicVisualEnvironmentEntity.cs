using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LogicVisualEnvironmentEntityData")]
	public class LogicVisualEnvironmentEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "LogicVisualEnvironment";

		public LogicVisualEnvironmentEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

