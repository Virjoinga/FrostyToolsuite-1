using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CommanderEntityData")]
	public class CommanderEntity : GameComponentEntity
	{
		public new dynamic Data => data;

		public CommanderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

