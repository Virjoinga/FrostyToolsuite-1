using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CameraEnterAreaTriggerEntityData")]
	public class CameraEnterAreaTriggerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CameraEnterAreaTrigger";

		public CameraEnterAreaTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

