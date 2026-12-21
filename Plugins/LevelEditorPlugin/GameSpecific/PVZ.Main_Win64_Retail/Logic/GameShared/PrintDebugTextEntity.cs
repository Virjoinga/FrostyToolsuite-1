using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PrintDebugTextEntityData")]
	public class PrintDebugTextEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PrintDebugText";
		public override dynamic Realm => Data.Realm;

		public PrintDebugTextEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

