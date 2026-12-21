using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VaseRandomDataEntityData")]
	public class VaseRandomDataEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "VaseRandomData";

		public VaseRandomDataEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

