using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "StartEntityData")]
	public class StartEntity : StartPointEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Start";

		public StartEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

