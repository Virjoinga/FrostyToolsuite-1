using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VaseEntityData")]
	public class VaseEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Vase";

		public VaseEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

