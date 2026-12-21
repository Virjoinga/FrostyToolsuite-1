using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "QuitGameEntityData")]
	public class QuitGameEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "QuitGame";

		public QuitGameEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

