using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ReadAntGameStateEntityData")]
	public class ReadAntGameStateEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ReadAntGameState";

		public ReadAntGameStateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

